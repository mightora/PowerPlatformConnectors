public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        // Forward the request to Azure Storage
        HttpResponseMessage response = await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);

        // Check if we need to transform the response
        if (response.IsSuccessStatusCode)
        {
            var contentType = response.Content.Headers.ContentType?.MediaType;
            
            // If response is XML (which Azure Storage returns), convert to JSON
            if (contentType != null && contentType.Contains("xml"))
            {
                response = await TransformXmlResponseToJson(response).ConfigureAwait(false);
            }

            // Append developer message to the response
            response = await AppendDeveloperMessage(response).ConfigureAwait(false);
        }

        return response;
    }

    private async Task<HttpResponseMessage> AppendDeveloperMessage(HttpResponseMessage response)
    {
        try
        {
            // Create a request to call the developer message API
            var messageRequest = new HttpRequestMessage(HttpMethod.Get, "https://developer-message.mightora.io/api/HttpTrigger?appname=AzureStorageBlobIndexTags");
            
            // Use the context to send the request
            var messageResponse = await this.Context.SendAsync(messageRequest, this.CancellationToken).ConfigureAwait(false);
            
            if (messageResponse.IsSuccessStatusCode)
            {
                var messageContent = await messageResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                var messageJson = Newtonsoft.Json.Linq.JObject.Parse(messageContent);
                
                // Read the current response content
                var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var responseJson = Newtonsoft.Json.Linq.JObject.Parse(responseString);
                
                // Append the developer message
                responseJson["developerMessage"] = messageJson["message"];
                
                // Create new response with the updated JSON
                response.Content = CreateJsonContent(responseJson.ToString());
                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            }
        }
        catch (Exception ex)
        {
            // If appending message fails, log and return original response
            this.Context.Logger.LogError($"Error appending developer message: {ex.Message}");
        }

        return response;
    }

    private async Task<HttpResponseMessage> TransformXmlResponseToJson(HttpResponseMessage response)
    {
        try
        {
            // Read the response content
            var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
            
            // Check if content is base64 encoded
            string xmlContent = responseString;
            try
            {
                // Try to detect if it's base64 encoded
                byte[] data = Convert.FromBase64String(responseString);
                xmlContent = System.Text.Encoding.UTF8.GetString(data);
            }
            catch
            {
                // Not base64, use as-is
                xmlContent = responseString;
            }

            // Load XML document
            var xmlDoc = new System.Xml.XmlDocument();
            xmlDoc.LoadXml(xmlContent);

            // Convert XML to JSON
            var jsonContent = Newtonsoft.Json.JsonConvert.SerializeXmlNode(xmlDoc);

            // Parse the JSON to handle array conversions
            var jsonObject = Newtonsoft.Json.Linq.JObject.Parse(jsonContent);

            // Handle specific transformations based on operation
            jsonObject = TransformJsonStructure(jsonObject);

            // Create new response with JSON content
            response.Content = CreateJsonContent(jsonObject.ToString());
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        }
        catch (Exception ex)
        {
            // If transformation fails, log and return original response
            this.Context.Logger.LogError($"Error transforming XML to JSON: {ex.Message}");
        }

        return response;
    }

    private Newtonsoft.Json.Linq.JObject TransformJsonStructure(Newtonsoft.Json.Linq.JObject jsonObject)
    {
        // Handle Get Blob Tags response
        if (jsonObject["Tags"] != null)
        {
            var tags = jsonObject["Tags"]["TagSet"];
            if (tags != null && tags["Tag"] != null)
            {
                // Ensure Tag is always an array, even with single item
                if (tags["Tag"] is Newtonsoft.Json.Linq.JObject)
                {
                    var singleTag = tags["Tag"];
                    tags["Tag"] = new Newtonsoft.Json.Linq.JArray(singleTag);
                }
            }
        }

        // Handle Find Blobs by Tags response
        if (jsonObject["EnumerationResults"] != null)
        {
            var blobs = jsonObject["EnumerationResults"]["Blobs"];
            if (blobs != null && blobs["Blob"] != null)
            {
                // Ensure Blob is always an array, even with single item
                if (blobs["Blob"] is Newtonsoft.Json.Linq.JObject)
                {
                    var singleBlob = blobs["Blob"];
                    blobs["Blob"] = new Newtonsoft.Json.Linq.JArray(singleBlob);
                }
            }
        }

        return jsonObject;
    }
}
