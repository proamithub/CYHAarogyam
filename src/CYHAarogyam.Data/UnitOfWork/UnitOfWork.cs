using System.Data;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Repositories;
using CYHAarogyam.Data.Context;
using CYHAarogyam.Data.Repositories;

namespace CYHAarogyam.Data.UnitOfWork;

/// <summary>
/// Manages a scoped SQL connection, optional transaction, and lazy-initialized Stored Procedure repositories.
/// </summary>
public sealed class UnitOfWork(IDbConnectionFactory connectionFactory) : IUnitOfWork
{
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;
    private bool _disposed;

    private ICommonRepository? _common;
    private ITherapyRepository? _therapies;
    private ITreatmentRepository? _treatments;
    private IDoctorRepository? _doctors;
    private IBlogRepository? _blogs;
    private ITestimonialRepository? _testimonials;
    private IProductRepository? _products;
    private IConsultationRepository? _consultations;
    private IAdminRepository? _admin;

    public ICommonRepository Common => _common ??= new CommonRepository(GetOpenConnection, GetCurrentTransaction);
    public ITherapyRepository Therapies => _therapies ??= new TherapyRepository(GetOpenConnection, GetCurrentTransaction);
    public ITreatmentRepository Treatments => _treatments ??= new TreatmentRepository(GetOpenConnection, GetCurrentTransaction);
    public IDoctorRepository Doctors => _doctors ??= new DoctorRepository(GetOpenConnection, GetCurrentTransaction);
    public IBlogRepository Blogs => _blogs ??= new BlogRepository(GetOpenConnection, GetCurrentTransaction);
    public ITestimonialRepository Testimonials => _testimonials ??= new TestimonialRepository(GetOpenConnection, GetCurrentTransaction);
    public IProductRepository Products => _products ??= new ProductRepository(GetOpenConnection, GetCurrentTransaction);
    public IConsultationRepository Consultations => _consultations ??= new ConsultationRepository(GetOpenConnection, GetCurrentTransaction);
    public IAdminRepository Admin => _admin ??= new AdminRepository(GetOpenConnection, GetCurrentTransaction);

    private IDbConnection GetOpenConnection()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _connection ??= connectionFactory.CreateConnection();
        if (_connection.State != ConnectionState.Open)
        {
            _connection.Open();
        }

        return _connection;
    }

    private IDbTransaction? GetCurrentTransaction() => _transaction;

    public void BeginTransaction()
    {
        if (_transaction is not null)
        {
            return;
        }

        _transaction = GetOpenConnection().BeginTransaction();
    }

    public void Commit()
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            _transaction.Commit();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Rollback()
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            _transaction.Rollback();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _transaction?.Dispose();
        _transaction = null;

        _connection?.Dispose();
        _connection = null;

        _disposed = true;
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
