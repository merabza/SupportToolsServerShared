namespace SupportToolsServerApiContracts.Models;

//პროექტის შაბლონი, SupportToolsParameters.ProjectModelTemplates-ის ჩანაწერი (არ აგერიოთ ProjectTemplates-ში, პროექტების
//შემქმნელის შაბლონებში): სახელი და პროექტის მთელი პარამეტრები ერთ JSON დოკუმენტად (Content). სერვერი Content-ს არ
//შლის და არ ამოწმებს მის აგებულებას, რადგან შაბლონის ტექსტში {ProjectName}-ის მსგავსი კონსტრუქციები სხვა ჩანაწერების
//სახელების ადგილასაც შეიძლება იყოს. Content-ში KeyGuidPart-ია, ამიტომ ის საიდუმლოა და არსად იბეჭდება. upsert-ში
//Version მოსალოდნელი ვერსიაა: 0 ნიშნავს ახალ ჩანაწერს, N კი განახლებას მხოლოდ მაშინ, თუ სერვერზე შენახული ვერსია N-ია
public sealed class StsProjectModelTemplateDataModel
{
    //შიგთავსის ზღვარი UTF-8 ბაიტებში (1 MiB)
    public const int ContentMaxBytes = 1024 * 1024;

    public required string Name { get; set; }
    public required string Content { get; set; }
    public int Version { get; set; }
}