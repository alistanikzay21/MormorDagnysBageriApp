using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.DTOs;
using MormorDagnysBageri.Models;
using MormorDagnysBageri.Repositories;

namespace MormorDagnysBageri.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<List<SupplierDto>> GetAllAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();

        var supplierDtos = new List<SupplierDto>();

        foreach (var supplier in suppliers)
        {
            supplierDtos.Add(new SupplierDto
            {
                SupplierID = supplier.SupplierID,
                Name = supplier.Name,
                Address = supplier.Address,
                ContactPerson = supplier.ContactPerson,
                Phone = supplier.Phone,
                Email = supplier.Email
            });
        }

        return supplierDtos;
    }

    public async Task AddAsync(SupplierDto supplier)
    {
        var newSupplier = new Supplier
        {
            Name = supplier.Name,
            Address = supplier.Address,
            ContactPerson = supplier.ContactPerson,
            Phone = supplier.Phone,
            Email = supplier.Email
        };

        await _supplierRepository.AddAsync(newSupplier);
    }

    public async Task DeleteAsync(int supplierId)
    {
        await _supplierRepository.DeleteAsync(supplierId);
    }
}