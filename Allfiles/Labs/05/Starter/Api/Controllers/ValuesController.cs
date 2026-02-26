using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace SimpleApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValuesController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<string>> Get() => new[] { "value1", "value2" };

    [HttpGet("{id}")]
    public ActionResult<string> Get(int id) => "value";

    [HttpPost]
    public IActionResult Post([FromBody] string value) => NoContent();

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] string value) => NoContent();

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) => NoContent();
}
