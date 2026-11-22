using ERP.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ERP.Infrastructure.Helpers
{
    public  class EmailBodybuilder: IEmailBodyBuilder
    {
        public  string GenerateEmailBody(string template,Dictionary<string, string> templateModel)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var resourceName =
                $"ERP.Infrastructure.Templetes.{template}.html";
           
            using var stream = assembly.GetManifestResourceStream(resourceName);

            if (stream is null)
                throw new FileNotFoundException(
                    $"Email template '{template}' was not found.");

            using var reader = new StreamReader(stream);

            var body = reader.ReadToEnd();

            foreach (var item in templateModel)
                body = body.Replace(item.Key, item.Value);

            return body;
        }

    }
}
