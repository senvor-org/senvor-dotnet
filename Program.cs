using System.Net.Http.Headers;
using System.Text;

var http = new HttpClient();
http.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", Environment.GetEnvironmentVariable("SENVOR_API_KEY"));
http.DefaultRequestHeaders.Add("Idempotency-Key", "welcome/user_123");

var request = new HttpRequestMessage(HttpMethod.Post, "https://app.usesenvor.com/api/transactional");
request.Content = new StringContent("""
    {
      "to": "ada@example.com",
      "from_name": "Acme",
      "from_address": "hi@acme.com",
      "subject": "Welcome to Acme",
      "html": "<p>Hi Ada, thanks for signing up!</p>",
      "text": "Hi Ada, thanks for signing up!"
    }
    """, Encoding.UTF8, "application/json");

var response = await http.SendAsync(request);
var body = await response.Content.ReadAsStringAsync();
if (!response.IsSuccessStatusCode) throw new Exception($"senvor: {body}");
Console.WriteLine(body);
