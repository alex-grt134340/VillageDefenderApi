using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebServicesExamples.DAO;
using WebServicesExamples.Models;

namespace WebServicesExamples.Controllers
{
    public class PlayerController : Controller
    {
        private string S1 = "4bc5b0d2";

        //CREATE
        [HttpPost]
        [Route("/PostPlayer")]
        public int PostPlayer([FromBody] Player player)
        {
            Player? found = PlayerDAO.Instance.GetPlayerByUsername(player.Username);
            if (found != null)
            {
                return -1;
            }
            else
            {
                return PlayerDAO.Instance.AddPlayer(player) ? 1 : 0;
            }
        }

        [HttpPost]
        [Route("/CreateAccount")]
        public HttpResponseMessage CreateAccount([FromBody] Player player)
        {
            HttpResponseMessage result;
            
            if (!System.Text.RegularExpressions.Regex.IsMatch(player.Username, @"^[a-zA-Z''-'\s]{1,40}$"))
            {
                result = new HttpResponseMessage(HttpStatusCode.Forbidden);
                result.ReasonPhrase = "This nickname isn't valid, please ensure your nickname is correct.";
            }
            else if (String.IsNullOrEmpty(player.Password))
            {
                result = new HttpResponseMessage(HttpStatusCode.Forbidden);
                result.ReasonPhrase = "This password isn't valid, please ensure your password is correct.";
            }
            else
            {
                //player.S1 = ShaTool.GenerateRandomString(8);
                //player.Password += player.S1;

                player.Password += S1;

                string hashedPassword = ShaTool.GenerateSHA256String(player.Password);

                player.Password = hashedPassword;

                if (PlayerDAO.Instance.AddPlayer(player))
                {
                    result = new HttpResponseMessage(HttpStatusCode.OK);
                }
                else
                {
                    result = new HttpResponseMessage(HttpStatusCode.InternalServerError);
                    result.ReasonPhrase = "An Error occured, please try again later.";
                }
            }

            return result;
        }

        //RESEARCH
        [HttpGet]
        [Route("/GetPlayer")]
        public Player GetPlayer([FromBody] string username)
        {
            Player? found = PlayerDAO.Instance.GetPlayerByUsername(username);

            if (found != null)
            {
                return found;
            }

            return new Player() { Id = 0 };
        }

        [HttpPost]
        [Route("/Login")]
        public HttpResponseMessage Login([FromBody] Player player)
        {
            HttpResponseMessage result;

            player.Password += S1;

            string hashedPassword = ShaTool.GenerateSHA256String(player.Password);

            player.Password = hashedPassword;

            Player? found = PlayerDAO.Instance.GetPlayerByPlayerLogin(player.Username, player.Password);

            if (found == null)
            {
                result = new HttpResponseMessage(HttpStatusCode.Forbidden);
                result.ReasonPhrase = "This e-mail address or password isn't valid, please ensure your e-mail address or password is correct.";
            }
            else
            {
                result = new HttpResponseMessage(HttpStatusCode.OK);
                result.ReasonPhrase = "Connected.";
                // TODO data?
            }

            return result;
        }

        //UPDATE
        [HttpPut]
        [Route("/PutPlayerName")]
        public int PutPlayer([FromBody] List<string> data)
        {
            string oldName = data[0];
            string newName = data[1];

            Player? found = PlayerDAO.Instance.GetPlayerByUsername(oldName);

            if (found != null)
            {
                return PlayerDAO.Instance.UpdatePlayerName(oldName, newName) ? 1 : 0;
            }
            else
            {
                return -1;
            }
        }

        //DELETE
        [HttpDelete]
        [Route("/DeletePlayer")]
        public int DeletePlayer(string username)
        {
            Player? found = PlayerDAO.Instance.GetPlayerByUsername(username);

            if (found != null)
            {
                return PlayerDAO.Instance.DeletePlayerWithUsername(username) ? 1 : 0;
            }

            return -1;

        }
    }
}
