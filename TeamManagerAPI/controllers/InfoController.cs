using Microsoft.AspNetCore.Mvc;
using Serilog;
using Microsoft.AspNetCore.Http;
using TeamManagerAPI.services;

namespace TeamManagerAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            IP = HttpContext.Connection.LocalIpAddress?.ToString(),
            Hostname = Environment.MachineName
        });
    }

    [HttpGet("test-email")]
    public async Task<IActionResult> TestEmail(
        [FromServices] EmailService emailService)
    {
        await emailService.SendEmailAsync(
            "test@test.com",
            "TeamFlow Test",
            "<h1>Email works 🎉</h1>");

        return Ok("Email sent");
    }

    [HttpGet("log-test")]
    public IActionResult LogTest()
    {
        Log.Information("Test log from {Container}", Environment.MachineName);

        return Ok(new
        {
            Message = "Log sent",
            Container = Environment.MachineName
        });
    }

    [HttpGet("session")]
    public IActionResult SessionTest()
    {
        var count = HttpContext.Session.GetInt32("count") ?? 0;

        count++;

        HttpContext.Session.SetInt32("count", count);

        return Ok(new
        {
            Count = count,
            Container = Environment.MachineName
        });
    }
}