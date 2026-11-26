using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Application.Models
{
    public class PermissionsModel
    {
        public PermissionsModel()
        {
        }

        public RuleModel Rule { get; set; } = default!;

        public List<ActionModel>? Actions { get; set; }

        public List<PermissionsModel>? Childs { get; set; }
    }
}
