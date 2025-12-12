using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserService.Application.Exceptions
{
    public class UserNotFoundException : Exception
        {
        public UserNotFoundException(int id) : base($"User with ID {id} not found")
        {
        }
    }


}
