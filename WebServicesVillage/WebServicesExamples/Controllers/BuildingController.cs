using Microsoft.AspNetCore.Mvc;
using WebService.Models;
using WebServicesExamples.DAO;

namespace WebServicesExamples.Controllers
{
    public class BuildingController : Controller
    {
        [HttpPost]
        [Route("PostBuilding")]
        public bool AddBuilding([FromBody] Building building)
        {
            return BuildingDAO.Instance.AddBuilding(building);
        }

        [HttpGet]
        [Route("GetBuildingById/{buildingId}")]
        public IActionResult GetBuildingById(int buildingId)
        {
            Building result = BuildingDAO.Instance.GetBuildingById(buildingId);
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
        [Route("GetBuildingsByVillageId/{villageId}")]
        public IActionResult GetBuildingsByVillageId(int villageId)
        {
            List<Building> result = BuildingDAO.Instance.GetBuildingsByVillageId(villageId);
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
        [Route("PutBuilding")]
        public bool UpdateBuilding([FromBody] Building building)
        {
            return BuildingDAO.Instance.UpdateHpBuilding(building);
        }

        [HttpDelete]
        [Route("DeleteBuildingWithId/{buildingId}")]
        public bool DeleteBuildingWithId(int buildingId)
        {
            return BuildingDAO.Instance.DeleteBuildingWithId(buildingId);
        }
    }
}