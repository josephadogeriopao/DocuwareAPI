using System.ServiceModel.Channels;

namespace OPAOWebService.Server.Factories.Interfaces
{
    /// <summary>
    /// Defines a provider for configuring and supplying WCF <see cref="Binding"/> instances
    /// used to communicate with the iasWorld Transaction service.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 10-DEC-2026</para>
    /// <para><strong>Version:</strong> 2.0.0</para>
    /// <para><strong>File:</strong> ITransactionBindingProvider.cs</para>
    /// </remarks>
    public interface ITransactionBindingProvider
    {
        /// <summary>
        /// Creates and configures a WCF <see cref="Binding"/> for the transaction service endpoint.
        /// </summary>
        /// <returns>A configured <see cref="Binding"/> instance.</returns>
        Binding GetBinding();
    }
}
