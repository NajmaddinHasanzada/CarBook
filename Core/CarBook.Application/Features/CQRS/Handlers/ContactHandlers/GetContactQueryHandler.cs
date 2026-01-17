using CarBook.Application.Features.CQRS.Results.ContactResults;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.ContactHandlers
{
    public class GetContactQueryHandler
    {
        private readonly IRepository<Contact> _repository;
        public GetContactQueryHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetContactByIdQueryResult>> Handle()
        {
            var Contacts = await _repository.GetAllAsync();
            return Contacts.Select(b => new GetContactByIdQueryResult
            {
                Id = b.Id,
                Name = b.Name,
                Email = b.Email,
                Subject = b.Subject,
                Message = b.Message,
                SendDate = b.SendDate
            }).ToList();
        }
    }
}
