using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Core.Interfaces;

/// <summary>
/// Coordinates SQL Server connection, transactions, and all Stored Procedure repositories.
/// </summary>
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    ICommonRepository Common { get; }
    ITherapyRepository Therapies { get; }
    ITreatmentRepository Treatments { get; }
    IDoctorRepository Doctors { get; }
    IBlogRepository Blogs { get; }
    ITestimonialRepository Testimonials { get; }
    IProductRepository Products { get; }
    IConsultationRepository Consultations { get; }
    IAdminRepository Admin { get; }

    void BeginTransaction();
    void Commit();
    void Rollback();
}
