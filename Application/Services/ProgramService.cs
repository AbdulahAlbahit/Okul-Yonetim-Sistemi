using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProgramService(
        IProgramRepo programRepo,
        ISinifRepo sinifRepo,
        IDonemRepo donemRepo,
        IMufredatRepo mufredatRepo,
        IMapper mapper) : IProgramService
    {
        public async Task<ProgramDataDto> GetProgramBySinifIdAsync(int sinifId)
        {
            var programs = await programRepo.GetProgramBySinifIdAsync(sinifId);
            return MapToProgramDataDto(programs);
        }

        public async Task<ProgramDataDto> GetProgramByHocaIdAsync(int hocaId)
        {
            var programs = await programRepo.GetProgramByHocaIdAsync(hocaId);
            return MapToProgramDataDto(programs);
        }

        public async Task<MufredatKontrolDto> CheckMufredatUygunlukAsync(int sinifId)
        {
            var sinif = await sinifRepo.GetSinifById(sinifId)
                ?? throw new InvalidOperationException($"ID={sinifId} olan sınıf bulunamadı.");

            var programs = await programRepo.GetProgramBySinifIdAsync(sinifId);
            var uyumsuzluklar = await ValidateMufredatHoursAsync(sinif, programs.Select(p => p.ders_Id).ToList());

            return new MufredatKontrolDto
            {
                SinifId = sinif.Sinif_Id,
                SinifNo = sinif.SinifNo,
                UygunMu = uyumsuzluklar.Count == 0,
                Uyumsuzluklar = uyumsuzluklar
            };
        }

        public async Task<ProgramDataDto> ReplaceWeeklyProgramAsync(int sinifId, UpdateAndCreateProgramDto programDto)
        {
            var sinif = await sinifRepo.GetSinifById(sinifId)
                ?? throw new InvalidOperationException($"ID={sinifId} olan sınıf bulunamadı.");

            int? donemId = (await donemRepo.GetActiveAsync())?.Id;
            var newPrograms = new List<Program>();
            var classSlots = new HashSet<(Days Day, TimeOnly Time)>();

            foreach (var dailyEntry in programDto.ProgramData)
            {
                var day = dailyEntry.Key;
                foreach (var dto in dailyEntry.Value)
                {
                    if (!classSlots.Add((day, dto.time)))
                        throw new InvalidOperationException($"{day} günü saat {dto.time} için bu sınıfa birden fazla ders atanamaz.");

                    newPrograms.Add(new Program
                    {
                        Sinif_id = sinifId,
                        Day = day,
                        time = dto.time,
                        ders_Id = dto.ders_Id,
                        Per_id = dto.Hoca_Id,
                        DonemId = donemId
                    });
                }
            }

            await ValidateTeacherConflictsAsync(sinifId, donemId, newPrograms);

            var mufredatHatalari = await ValidateMufredatHoursAsync(sinif, newPrograms.Select(p => p.ders_Id).ToList());
            if (mufredatHatalari.Count > 0)
                throw new InvalidOperationException(string.Join(" ", mufredatHatalari));

            await programRepo.DeleteProgramsBySinifIdAsync(sinifId);
            await programRepo.AddProgramsAsync(newPrograms);

            return await GetProgramBySinifIdAsync(sinifId);
        }

        public async Task<ProgramDataDto> ReplaceDailyProgramAsync(int sinifId, Days day, List<ProgramDto> dailyProgram)
        {
            var sinif = await sinifRepo.GetSinifById(sinifId)
                ?? throw new InvalidOperationException($"ID={sinifId} olan sınıf bulunamadı.");

            int? donemId = (await donemRepo.GetActiveAsync())?.Id;
            var newPrograms = new List<Program>();
            var dayTimes = new HashSet<TimeOnly>();

            if (dailyProgram != null)
            {
                foreach (var dto in dailyProgram)
                {
                    if (!dayTimes.Add(dto.time))
                        throw new InvalidOperationException($"{day} günü saat {dto.time} için bu sınıfa birden fazla ders atanamaz.");

                    newPrograms.Add(new Program
                    {
                        Sinif_id = sinifId,
                        Day = day,
                        time = dto.time,
                        ders_Id = dto.ders_Id,
                        Per_id = dto.Hoca_Id,
                        DonemId = donemId
                    });
                }

                await ValidateTeacherConflictsAsync(sinifId, donemId, newPrograms);
            }

            await programRepo.DeleteProgramsBySinifIdAndDayAsync(sinifId, day);
            if (newPrograms.Count > 0)
                await programRepo.AddProgramsAsync(newPrograms);

            return await GetProgramBySinifIdAsync(sinifId);
        }

        public async Task<ProgramDetailDto?> UpdateSingleProgramAsync(int programId, UpdateSingleProgramDto updateDto)
        {
            var program = await programRepo.GetProgramByIdAsync(programId);
            if (program == null) return null;

            var classConflict = await programRepo.GetClassSlotConflictAsync(
                program.Sinif_id, program.Day, updateDto.time, program.DonemId, programId);
            if (classConflict != null)
                throw new InvalidOperationException($"{program.Day} günü saat {updateDto.time} diliminde bu sınıfta zaten bir ders var.");

            var teacherConflict = await programRepo.GetTeacherSlotConflictAsync(
                updateDto.Hoca_Id, program.Day, updateDto.time, program.DonemId, programId);
            if (teacherConflict != null)
                throw new InvalidOperationException($"Öğretmen (ID={updateDto.Hoca_Id}) {program.Day} günü saat {updateDto.time} diliminde '{teacherConflict.Sinif?.SinifNo}' sınıfında derse sahip.");

            program.time = updateDto.time;
            program.ders_Id = updateDto.ders_Id;
            program.Per_id = updateDto.Hoca_Id;

            await programRepo.UpdateProgramAsync(program);

            var updatedProgram = await programRepo.GetProgramByIdAsync(programId);
            return mapper.Map<ProgramDetailDto>(updatedProgram);
        }

        public async Task<bool> DeleteSingleProgramAsync(int programId)
        {
            return await programRepo.DeleteProgramAsync(programId);
        }

        public async Task<bool> DeleteAllProgramsBySinifIdAsync(int sinifId)
        {
            return await programRepo.DeleteProgramsBySinifIdAsync(sinifId);
        }

        private async Task ValidateTeacherConflictsAsync(int sinifId, int? donemId, List<Program> candidates)
        {
            var teacherIds = candidates.Select(c => c.Per_id).Distinct().ToList();
            foreach (var teacherId in teacherIds)
            {
                var teacherPrograms = await programRepo.GetTeacherConflictsAsync(teacherId, sinifId, donemId);
                var busySlots = teacherPrograms
                    .Select(p => (p.Day, p.time, SinifNo: p.Sinif?.SinifNo ?? p.Sinif_id.ToString()))
                    .ToList();

                foreach (var candidate in candidates.Where(c => c.Per_id == teacherId))
                {
                    var match = busySlots.FirstOrDefault(b => b.Day == candidate.Day && b.time == candidate.time);
                    if (match != default)
                        throw new InvalidOperationException($"Öğretmen (ID={teacherId}) {candidate.Day} günü saat {candidate.time} diliminde '{match.SinifNo}' sınıfında derse sahip.");
                }
            }
        }

        private async Task<List<string>> ValidateMufredatHoursAsync(Sinif sinif, List<int> scheduledDersIds)
        {
            var errors = new List<string>();
            if (!sinif.AkademikYilId.HasValue) return errors;

            var mufredatList = await mufredatRepo.GetAllAsync(sinif.AkademikYilId.Value, sinif.Seviye, sinif.Alan);
            if (mufredatList.Count == 0) return errors;

            var actualCounts = scheduledDersIds
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var item in mufredatList)
            {
                int actual = actualCounts.TryGetValue(item.DersId, out var c) ? c : 0;
                if (actual != item.HaftalikSaat)
                    errors.Add($"{item.Ders?.DersAdi ?? $"Ders#{item.DersId}"} için haftalık {item.HaftalikSaat} saat gerekli, programda {actual} saat var.");
            }

            return errors;
        }

        private ProgramDataDto MapToProgramDataDto(List<Program> programs)
        {
            var result = new ProgramDataDto();

            if (programs == null || !programs.Any())
                return result;

            var groupedByDay = programs
                .OrderBy(p => p.Day)
                .ThenBy(p => p.time)
                .GroupBy(p => p.Day);

            foreach (var group in groupedByDay)
            {
                var mappedList = mapper.Map<List<ProgramDetailDto>>(group.ToList());

                for (int i = 0; i < group.Count(); i++)
                {
                    var entity = group.ElementAt(i);
                    var dto = mappedList[i];

                    dto.ders_Id = entity.ders_Id;
                    dto.Per_id = entity.Per_id;
                    dto.Sinif_id = entity.Sinif_id;
                    dto.DonemId = entity.DonemId;
                    if (entity.ders != null) dto.DersName = entity.ders.DersAdi;
                    if (entity.Personel != null) dto.HocaName = entity.Personel.Name;
                    if (entity.Sinif != null) dto.Sinif_No = entity.Sinif.SinifNo;
                }

                result.ProgramDetailData.Add(group.Key, mappedList);
            }

            return result;
        }
    }
}
