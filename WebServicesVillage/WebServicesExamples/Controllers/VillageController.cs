using Microsoft.AspNetCore.Mvc;
using WebService.Models;
using WebServicesExamples.DAO;

namespace WebServicesExamples.Controllers
{
    public class VillageController : Controller
    {
        [HttpPost]
        [Route("PostVillage")]
        public bool AddVillage([FromBody] Village village)
        {
            return VillageDAO.Instance.AddVillage(village);
        }

        [HttpPost]
        [Route("PostVillage/{villageId}&{playerId}")]
        public bool AddVillageForPlayer(int villageId, int playerId)
        {
            return VillageDAO.Instance.AddVillageForPlayer(villageId, playerId);
        }

        [HttpGet]
        [Route("GetVillageByVillageId/{villageId}")]
        public IActionResult GetVillageById(int villageId)
        {
            Village result = VillageDAO.Instance.GetVillageById(villageId);
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpGet]
        [Route("GetVillageList")]
        public IActionResult GetVillageList()
        {
            List<Village> result = VillageDAO.Instance.GetVillageList();
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpPut]
        [Route("PutVillage")]
        public bool UpdateVillage([FromBody] Village village)
        {
            return VillageDAO.Instance.UpdateVillage(village);
        }

        [HttpDelete]
        [Route("DeleteVillageWithId/{villageId}")]
        public bool DeleteVillageWithId(int villageId)
        {
            return VillageDAO.Instance.DeleteVillageWithId(villageId);
        }

    }
}
