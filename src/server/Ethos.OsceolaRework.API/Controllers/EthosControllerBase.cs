using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace Ethos.OsceolaRework.API.Controllers
{
    public class EthosControllerBase : ControllerBase
    {
        [FromHeader]
        public int? OrgId { get; set; }

        [FromHeader]
        public int? DivisionId { get; set; }

        [FromHeader] public List<int> DivisionOrgs { get; set; } = new();
    }
}