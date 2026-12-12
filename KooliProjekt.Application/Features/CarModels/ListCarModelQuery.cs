using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.Identity.Client;

namespace KooliProjekt.Application.Features.CarModels
{
    public class ListCarModelQuery : IRequest<OperationResult<PagedResult<CarModelDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int? Id { get; set; }
        public string Name { get; set; }
        public int? CarManufacturerId { get; set; }

        public decimal? TimePriceFrom { get; set; }
        public decimal? TimePriceTo { get; set; }

        public decimal? KmPriceFrom { get; set; }
        public decimal? KmPriceTo { get; set; }
    }
}