using CarBook.Application.Features.CQRS.Results.CarResults;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.CarHandlers
{
    public class GetCarQueryHandler
    {
        private readonly IRepository<Car> _repository;
        public GetCarQueryHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetCarQueryResult>> Handle()
        {
            var values = await _repository.GetAllAsync();
            return values.Select(c => new GetCarQueryResult
            {
                Id = c.Id,
                BrandId = c.BrandId,
                BigImageUrl = c.BigImageUrl,
                Fuel = c.Fuel,
                Km = c.Km,
                CoverImageUrl = c.CoverImageUrl,
                Luggage = c.Luggage,
                Model = c.Model,
                Seat = c.Seat,
                Transmission = c.Transmission
            }).ToList();
        }
    }
}
