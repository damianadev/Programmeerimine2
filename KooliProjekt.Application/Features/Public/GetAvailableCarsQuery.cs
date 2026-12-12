using KooliProjekt.Application.Dto;
using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class GetAvailableCarsQuery : IRequest<List<CarDto>>
    {
        public int? CarModelId { get; set; }
        public int? CarManufacturerId { get; set; }
        public string Name { get; set; }
        public decimal? TimePriceFrom { get; set; }
        public decimal? TimePriceTo { get; set; }
        public decimal? KmPriceFrom { get; set; }
        public decimal? KmPriceTo { get; set; }
    }
}