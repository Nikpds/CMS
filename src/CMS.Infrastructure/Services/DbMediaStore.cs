using CMS.Domain.Exceptions;
using CMS.Domain.Interfaces;
using CMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CMS.Infrastructure.Services;

public class DbMediaStore : IMediaStore
{
	private readonly CmsDbContext _context;

	public DbMediaStore(CmsDbContext context)
	{
		_context = context;
	}

	public async Task<byte[]> ReadAsync(Guid mediaId, CancellationToken cancellationToken = default)
	{
		var asset = await _context.MediaAssets
			.AsNoTracking()
			.FirstOrDefaultAsync(m => m.Id == mediaId, cancellationToken)
			?? throw new NotFoundException("MediaAsset", mediaId);

		return asset.Data;
	}

	public async Task WriteAsync(Guid mediaId, byte[] data, CancellationToken cancellationToken = default)
	{
		var asset = await _context.MediaAssets
			.FirstOrDefaultAsync(m => m.Id == mediaId, cancellationToken)
			?? throw new NotFoundException("MediaAsset", mediaId);

		asset.Data = data;
		asset.FileSizeBytes = data.Length;
		await _context.SaveChangesAsync(cancellationToken);
	}

	public async Task DeleteAsync(Guid mediaId, CancellationToken cancellationToken = default)
	{
		var asset = await _context.MediaAssets
			.FirstOrDefaultAsync(m => m.Id == mediaId, cancellationToken)
			?? throw new NotFoundException("MediaAsset", mediaId);

		_context.MediaAssets.Remove(asset);
		await _context.SaveChangesAsync(cancellationToken);
	}
}
