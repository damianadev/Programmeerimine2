using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetCarInformationQueryHandler : IRequestHandler<GetCarInformationQuery, CarDto>
    {
        private readonly ApplicationDbContext _context;

        public GetCarInformationQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CarDto> Handle(GetCarInformationQuery request, CancellationToken cancellationToken)
        {
            return await _context.Cars
                .Where(x => x.Id == request.Id)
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
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
