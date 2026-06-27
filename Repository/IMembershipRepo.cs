using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IMembershipRepo
    {
        void AddMembership(Membership membership);

        List<Membership> GetAllMemberships();

        Membership GetMembershipById(Guid id);

        void UpdateMembership(Membership membership);

        void RemoveMembership(Guid id);
    }
}