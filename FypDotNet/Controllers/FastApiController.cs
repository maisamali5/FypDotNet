using FypDotNet.Models;
using FypDotNet.Models.Entities;
using FypDotNet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using System;
using System.Buffers.Text;
using System.Drawing;
using System.Text.Json;
using static FypDotNet.Models.Entities.FastApiPayload;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;



namespace FypDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FastApiController : ControllerBase
    {
        private readonly HttpClient httpClient;
        private readonly IEmbeddingService _embeddingService;
        private readonly ApplicationDbContext db;
        private readonly UserSessionCreation _session;


        public FastApiController( HttpClient http, IEmbeddingService embedding, ApplicationDbContext db, UserSessionCreation session)
        {
            httpClient = http;
            _embeddingService = embedding;
            this.db = db;
            _session = session;
        }

        [HttpGet("detect")]
        public async Task<IActionResult> DetectFace([FromServices] ApplicationDbContext db)
        {
            var response = await httpClient.GetAsync("http://127.0.0.1:8000/detect/json");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "FastAPI request failed");

            var json = await response.Content.ReadAsStringAsync();
            var payload = JsonSerializer.Deserialize<FastApiPayloadDto>(json);

            //var face = 0;
            //var product = payload.Detections.Where(d => d.Type == "product").FirstOrDefault();

            foreach (var detection in payload.Detections)
            {
                if (detection.Type == "face" && !string.IsNullOrEmpty(detection.FaceImg))
                {
                    float[] emb = _embeddingService.GenerateEmbedding(detection.FaceImg);

                    // Perform similarity search
                    var nearest = await db.Users
                        .OrderBy(f => f.FaceEmbadding.CosineDistance(new Vector(emb)))
                        .FirstOrDefaultAsync();
                    
                    if (nearest == null)
                        continue;

                    // Creating new shopping session
                    var session = await _session.CreateSessionAsync(nearest.UserId);

                    //var session = new ShoppingSession
                    //{
                    //    StartTime = DateTime.UtcNow,
                    //    EndTime = DateTime.UtcNow.AddHours(1), // Example: session lasts 1 hour
                    //    TotalAmount = 0,
                    //    Status = "Active",
                    //    UserId = nearest.UserId,
                    //};
                    //db.ShoppingSessions.Add(session);
                    //db.SaveChanges();

                    foreach (var ProdDetection in payload.Detections.Where(d => d.Type == "product"))
                    {
                        // Save detected products to CartItems

                        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductName == ProdDetection.Class);
                        if (product == null)
                        {
                            continue;
                        }
                        var cartItem = new Cartitem
                        {
                            Quantity = 1,
                            SubTotal = product.Price,
                            AddedAt = DateTime.UtcNow,
                            SessionId = session.SessionId,
                            ProductId = product.ProductId
                        };
                        db.Cartitems.Add(cartItem);
                        db.SaveChanges();
                    }
                    return Ok(new
                    {
                        nearest.Name,
                        //nearest.FaceEmbadding,
                        //AddedProduct = product.ProductName,
                    });

                    //if (nearest != null)
                    //{


                    //    return Ok(new
                    //    {
                    //        NearestMatch = nearest.UserId,
                    //        nearest.Name,
                    //        nearest.FaceEmbadding

                    //    });
                    //}
                }
            }
            return Ok("No faces detected");
        }

        private IActionResult BadHttpRequestException(string v)
        {
            throw new NotImplementedException();
        }
    }
}
