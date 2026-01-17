using CarBook.Application.Features.CQRS.Commands.ContactCommands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.ContactHandlers
{
    public class UpdateContactCommandHandler
    {
        private readonly IRepository<Contact> _repository;
        public UpdateContactCommandHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateContactCommand command)
        {
            var Contact = await _repository.GetByIdAsync(command.Id);
            Contact.Name = command.Name;
            Contact.Email = command.Email;
            Contact.Subject = command.Subject;
            Contact.Message = command.Message;
            Contact.SendDate = command.SendDate;
            await _repository.UpdateAsync(Contact);
        }
    }
}
