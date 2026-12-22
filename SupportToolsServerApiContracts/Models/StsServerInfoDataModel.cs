using System.Collections.Generic;

namespace SupportToolsServerApiContracts.Models;

//პროექტის პარამეტრები ერთ სერვერსა და გარემოში, კლიენტის ServerInfos dictionary-ის ჩანაწერი (ServerInfoModel), პროექტის
//აგრეგატის ნაწილი (README G7): საკუთარი ვერსია არ აქვს და მისი ცვლილება პროექტის Version-ს ზრდის. ServerName და
//EnvironmentName სერვერისა და გარემოს სახელებია და ერთად ჩანაწერის გასაღებია: პროექტში ერთხელ გვხვდება, რეგისტრის
//გარეშე. კლიენტის dictionary-ის key სერვერზე არ მიდის. WebAgentNameForCheck ApiClient-ის სახელია; null ან ცარიელი
//ნიშნავს, რომ მითითება არ არის. არარსებული სახელები 404 ReferencedRecordsNotFound-ია. ServerSidePort 0-დან 65535-მდეა,
//0 ნიშნავს, რომ პორტი არ არის. AppSettings-ის ფაილები კანონიკური გზებია (README G3). AllowToolsList კლიენტის
//EProjectServerTools-ის სახელებია: სიმრავლეა, ამიტომ სერვერი მას სახელით დალაგებულს აბრუნებს (OrdinalIgnoreCase).
//OpenPort-ის ჩართვისას ინსტალაცია და საინსტალაციო სკრიპტი სერვისის Kestrel-ის პორტებს სერვერის firewall-ში ხსნის.
//SpaEnvMode Vite-ის mode-ია, რომლითაც პროექტის ამ სერვერზე გამოქვეყნებისას React ფრონტი იბილდება (dotnet publish
///p:SpaMode=...); null ნიშნავს, რომ csproj-ის ნაგულისხმევი (production) მოქმედებს.
//HtmlDeployFolder IsHtml ტიპის პროექტისთვის სერვერზე ფოლდერია (მაგ. /home/corpora/public_html), რომელშიც კლიენტის
//Update Html public_html-ის ფაილებს გაშლის; ეს სამიზნე სერვერის გზაა და კანონიკურ ფორმაში არ გადადის. null — არ არის.
//CurrentDatabaseParameters და NewDatabaseParameters null-ია, თუ ისინი არ არის
public sealed class StsServerInfoDataModel
{
    public required string ServerName { get; set; }
    public required string EnvironmentName { get; set; }
    public string? WebAgentNameForCheck { get; set; }
    public int ServerSidePort { get; set; }
    public string? ApiVersionId { get; set; }
    public string? AppSettingsJsonSourceFileName { get; set; }
    public string? AppSettingsEncodedJsonFileName { get; set; }
    public string? ServiceUserName { get; set; }
    public bool OpenPort { get; set; }
    public string? SpaEnvMode { get; set; }
    public string? HtmlDeployFolder { get; set; }

    //საიტის დომენი (მაგ. app.grammar.ge), რომელიც დროებით გვერდზე გადაირთვება
    public string? SiteDomain { get; set; }

    public List<string> AllowToolsList { get; set; } = [];
    public StsDatabaseParametersDataModel? CurrentDatabaseParameters { get; set; }
    public StsDatabaseParametersDataModel? NewDatabaseParameters { get; set; }
}