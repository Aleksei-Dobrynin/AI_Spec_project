namespace ArchiCRM.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFile(Stream stream, string fileName, string folder);
}
