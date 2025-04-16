using System.ComponentModel.DataAnnotations;

namespace project.DTOS.RoleDTOS
{
    public class UpdateRoleDTO
    {
      

        public string Id { get; set; }  // ID الخاص بالمستخدم
        public string RoleName { get; set; }  // اسم الدور الجديد
        public string RoleId { get; set; }  // ID الخاص بالدور  
    }
}
