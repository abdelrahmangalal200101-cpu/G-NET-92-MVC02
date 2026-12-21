using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;

namespace WebApplication2.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
    }
}
