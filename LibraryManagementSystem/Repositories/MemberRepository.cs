using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Exceptions;

namespace LibraryManagementSystem.Repositories
{
    public class MemberRepository
    {
        public static void AddMember(Member member)
        {
            Database.Members.Add(member);
        }

        public static void UpdateMember(string memberId, Member member)
        {
            Member existingMember = Database.Members.Find(M => M.MemberId == memberId);
            if (existingMember != null)
            {
                existingMember.Name = member.Name;
                existingMember.Phone = member.Phone;
                existingMember.Email = member.Email;
            }
        }

        public static void RemoveMember(string memberId)
        {
            Member removeMember = Database.Members.Find(M => M.MemberId == memberId);
            if (removeMember != null)
            {
                Database.Members.Remove(removeMember);
            }
            else
            {
                throw new MemberNotFoundException();
            }
        }

        public static Member GetMemberDetails(string memberId)
        {
            return Database.Members.Find(m => m.MemberId == memberId); 
        }

        public static bool MemberExists(string memberId)
        {
            Member memberExists = Database.Members.Find(m => m.MemberId == memberId);
            if (memberExists != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static List<Member> GetAllMembers()
        {
            return Database.Members;
        }
    }
}
