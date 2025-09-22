using System.ServiceModel;
using SIH.Contracts.Dtos;

namespace SIH.Contracts.Soap.Interfaces
{
    [ServiceContract]
    public interface IUserService
    {
        [OperationContract]
        UserDto GetById(long id);

        [OperationContract]
        List<UserDto> GetAll(int page, int pageSize);

        [OperationContract]
        long Create(string fullName, string email, string passwordHash);

        [OperationContract]
        bool Update(long id, string fullName, bool isActive);

        [OperationContract]
        bool Delete(long id);
    }
}