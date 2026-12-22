
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace ReadingTracker.Services.LibraryServices;

public static class CoverCache
{
	// Method to get the saved cover/image url
	private static string? PathFor(int? coverId) => Path.Combine(FileSystem.AppDataDirectory, "book_covers", $"cover_{coverId}.jpg");
	private static string? UrlFor(int? coverId) => $"https://covers.openlibrary.org/b/id/{coverId}-L.jpg";

	// Get image if exist otherwise give the url to the image
	public static string? GetSourceOfImage(int? coverId)
	{
		if (coverId is null || coverId <= 0) return null; // wrong cover id

		string pathToSavedOne = PathFor(coverId);
		return File.Exists(pathToSavedOne) ? pathToSavedOne : UrlFor(coverId); // If exist in saved images send the path otherwise sent the url
	}

	// Save it once through http 
	public static async Task SaveAsync(HttpClient httpClient, int? coverId)
	{
		// if something wrong with coverid or its already saved then return
		if (coverId is null || coverId <= 0 || File.Exists(PathFor(coverId))) return;

		try
		{
			Directory.CreateDirectory(Path.Combine(FileSystem.AppDataDirectory, "book_covers")); // Makes it if doesnt exit otherwise just do nothing
			byte[] bytes = await httpClient.GetByteArrayAsync(UrlFor(coverId));
			await File.WriteAllBytesAsync(PathFor(coverId), bytes);
		}
		catch (Exception e)
		{
			Debug.WriteLine("Exception from CoverCache: " + e.Message);
		}
	}
}
