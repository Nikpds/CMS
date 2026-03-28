namespace CMS.Domain.Interfaces;

public interface IMediaStore
{
	Task<byte[]> ReadAsync(Guid mediaId, CancellationToken cancellationToken = default);
	Task WriteAsync(Guid mediaId, byte[] data, CancellationToken cancellationToken = default);
	Task DeleteAsync(Guid mediaId, CancellationToken cancellationToken = default);
}
