using Application.DetailDto;
using Application.IServices;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuditLogService(IAuditLogRepo repo, IMapper mapper) : IAuditLogService
    {
        public async Task LogAsync(int? userId, string? girisNo, string islem, string entityAdi, string? entityId = null, string? detay = null)
        {
            var log = new AuditLog
            {
                UserId = userId,
                GirisNo = girisNo,
                Islem = islem,
                EntityAdi = entityAdi,
                EntityId = entityId,
                Detay = detay,
                Tarih = DateTime.UtcNow
            };
            await repo.AddAsync(log);
        }

        public async Task<PagedResultDto<AuditLogDetailDto>> GetPagedAsync(int page, int pageSize, string? entityAdi = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, entityAdi);
            return new PagedResultDto<AuditLogDetailDto>
            {
                Items = mapper.Map<List<AuditLogDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}

