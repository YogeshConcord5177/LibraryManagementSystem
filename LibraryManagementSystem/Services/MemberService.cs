using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Services
{
    public class MemberService
    {
        public static void AddMember(Member member)
        {
            MemberRepository.AddMember(member);
        }

        public static void UpdateMember(string memberId, Member member)
        {
            MemberRepository.UpdateMember(memberId, member);
        }

        public static void RemoveMember(string memberId)
        {
            MemberRepository.RemoveMember(memberId);
        }

        public static Member GetMemberDetails(string memberId)
        {
            return MemberRepository.GetMemberDetails(memberId);
        }

        public static bool MemberExists(string memberId)
        {
            return MemberRepository.MemberExists(memberId);
        }

        public static List<Member> GetAllMembers()
        {
            return MemberRepository.GetAllMembers();
        }
    }
}
