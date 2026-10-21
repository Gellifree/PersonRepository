using PersonRepository.Models;

namespace PersonRepository.Services;

public interface IPersonService
{
    Task<List<Person>> GetPeopleAsync();
    Task<List<Skill>> GetSkillsAsync();
    Task AddPersonAsync(string name, string team);
    Task AddSkillAsync(string name);
    Task AddSkillToPersonAsync(int personId, string skillName);
    Task RemoveSkillFromPersonAsync(int personId, int skillId);
    Task RecordHelpAsync(int personId, int skillId, DateTime when, string? notes);
    Task<List<PersonSkill>> GetHelpRecordsAsync();
    Task<List<PersonSkill>> GetHelpRecordsBySkillAsync(int skillId);
    Task UpdatePersonAsync(int personId, string name, string team);
    Task DeletePersonAsync(int personId);
    Task UpdatePersonSkillAsync(int personSkillId, string? notes, DateTime? helpedAt = null);
}
