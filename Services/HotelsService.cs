using Microsoft.EntityFrameworkCore;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.Contracts;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Results;
using AutoMapper;

namespace HotelListing.Api.Services;

public class HotelsService(HotelListingDbContext context, IMapper mapper) : IHotelsService
{
    public async Task<Result<IEnumerable<GetHotelsDto>>> GetHotelsAsync()
    {
        var hotels = await context.Hotels
            .Select(c => new GetHotelsDto(c.Id, c.Name, c.Address, c.Rating, c.CountryId))
            .ToListAsync();
        return Result<IEnumerable<GetHotelsDto>>.Success(hotels);
    }

    public async Task<Result<GetHotelDto>> GetHotelAsync(int id)
{
    var Hotel = await context.Hotels
        .Where(q => q.Id == id)
        .ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
        .FirstOrDefaultAsync();
        return Hotel is null ? Result<GetHotelDto>.NotFound() : Result<GetHotelDto>.Success(Hotel);
}

public async Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto createDto)
{
    var country = await context.Countries.FindAsync(createDto.CountryId)
        ?? throw new KeyNotFoundException("Country not found");
    var hotel = mapper.Map<Hotel>(createDto);
    Console.WriteLine($"Name: {createDto.Name}");
    context.Hotels.Add(hotel);
    await context.SaveChangesAsync();
    var returnObj = mapper.Map<GetHotelDto>(hotel);
    return Result<GetHotelDto>.Success(returnObj);
}

    public async Task<Result> UpdateHotelAsync(int id, UpdateHotelDto updateDto)
{
    var hotel = await context.Hotels.FindAsync(id) ?? throw new KeyNotFoundException("Hotel not found");
    hotel.Name = updateDto.Name;
    hotel.Address = updateDto.Address;
    hotel.Rating = updateDto.Rating;
    context.Hotels.Update(hotel);
    await context.SaveChangesAsync();
    return Result.Success();
}

public async Task<Result> DeleteHotelAsync(int id)
{
    var hotel = await context.Hotels.FindAsync(id) ?? throw new KeyNotFoundException("Hotel not found");
    context.Hotels.Remove(hotel);
    await context.SaveChangesAsync();
    return Result.Success();
}


    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels.AnyAsync(e => e.Id == id);
    }
    public async Task<bool> HotelExistsAsync(string name)
    {
        return await context.Hotels.AnyAsync(e => e.Name == name);
    }
}
