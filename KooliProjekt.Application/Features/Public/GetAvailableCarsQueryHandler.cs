using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KooliProjekt.Application.Features.Public
{
    public class GetAvailableCarsQueryHandler : IRequestHandler<GetAvailableCarsQuery, List<CarDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetAvailableCarsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CarDto>> Handle(GetAvailableCarsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Cars
                .Where(x => !x.IsReserved)
                .AsQueryable();

            if (request.CarModelId.HasValue)
            {
                query = query.Where(x => x.CarModelId == request.CarModelId.Value);
            }

            if (request.CarManufacturerId.HasValue)
            {
                query = query.Where(x => x.CarModel.CarManufacturerId == request.CarManufacturerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(x => x.CarModel.Name.Contains(request.Name.Trim()));
            }

            if (request.TimePriceFrom.HasValue)
            {
                query = query.Where(x => x.CarModel.TimePrice >= request.TimePriceFrom.Value);
            }

            if (request.TimePriceTo.HasValue)
            {
                query = query.Where(x => x.CarModel.TimePrice <= request.TimePriceTo.Value);
            }

            if (request.KmPriceFrom.HasValue)
            {
                query = query.Where(x => x.CarModel.KmPrice >= request.KmPriceFrom.Value);
            }

            if (request.KmPriceTo.HasValue)
            {
                query = query.Where(x => x.CarModel.KmPrice <= request.KmPriceTo.Value);
            }

            if ((request.CarModelId.HasValue && request.CarModelId.Value <= 0) ||
                (request.CarManufacturerId.HasValue && request.CarManufacturerId.Value <= 0) ||
                (request.TimePriceFrom.HasValue && request.TimePriceTo.HasValue && request.TimePriceFrom > request.TimePriceTo) ||
                (request.KmPriceFrom.HasValue && request.KmPriceTo.HasValue && request.KmPriceFrom > request.KmPriceTo))
            {
                return new List<CarDto>();
            }

            return await query
                .Select(x => new CarDto
                {
                    Id = x.Id,
                    IsReserved = x.IsReserved,
                    CarModelId = x.CarModelId,
                    CarModel = new CarModelDto
                    {
                        Id = x.CarModel.Id,
                        Name = x.CarModel.Name,
                        CarManufacturerId = x.CarModel.CarManufacturerId,
                        TimePrice = x.CarModel.TimePrice,
                        KmPrice = x.CarModel.KmPrice,
                        CarManufacturer = new CarManufacturerDto
                        {
                            Id = x.CarModel.CarManufacturer.Id,
                            Name = x.CarModel.CarManufacturer.Name
                        }
                    }
                })
                .ToListAsync(cancellationToken);
        }
    }
}