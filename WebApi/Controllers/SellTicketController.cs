using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using WebApi;

namespace WebApi.Controllers
{
    public class SellTicketController : ApiController
    {
        private DBModel db = new DBModel();

        // GET: api/SellTicket
        public IQueryable<SellTicket> GetSellTickets()
        {
            return db.SellTickets;
        }

        // GET: api/SellTicket/5
        [ResponseType(typeof(SellTicket))]
        public IHttpActionResult GetSellTicket(int id)
        {
            SellTicket sellTicket = db.SellTickets.Find(id);
            if (sellTicket == null)
            {
                return NotFound();
            }

            return Ok(sellTicket);
        }

        // PUT: api/SellTicket/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutSellTicket(int id, SellTicket sellTicket)
        {
            
            if (id != sellTicket.SellID)
            {
                return BadRequest();
            }

            db.Entry(sellTicket).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SellTicketExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/SellTicket
        [ResponseType(typeof(SellTicket))]
        public IHttpActionResult PostEvent(SellTicket sellTicket)
        {
            db.SellTickets.Add(sellTicket);
            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.InnerException is SqlException sqlEx &&
                    sqlEx.Message.Contains("The conversion of a datetime2 data type to a datetime data type resulted in an out-of-range value."))
                {
                    return BadRequest("Sell date is outside the valid range for SQL Server datetime type.");
                }
                return InternalServerError(ex);
            }

            return CreatedAtRoute("DefaultApi", new { id = sellTicket.SellID }, sellTicket);
        }

        // DELETE: api/SellTicket/5
        [ResponseType(typeof(SellTicket))]
        public IHttpActionResult DeleteSellTicket(int id)
        {
            SellTicket sellTicket = db.SellTickets.Find(id);
            if (sellTicket == null)
            {
                return NotFound();
            }

            db.SellTickets.Remove(sellTicket);
            db.SaveChanges();

            return Ok(sellTicket);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool SellTicketExists(int id)
        {
            return db.SellTickets.Count(e => e.SellID == id) > 0;
        }
    }
}