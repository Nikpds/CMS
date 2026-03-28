using CMS.Domain.Entities;
using CMS.Domain.Interfaces;
using CMS.Infrastructure;
using CMS.Infrastructure.Persistence;
using NetArchTest.Rules;

namespace CMS.Architecture.Tests;

public class LayerDependencyTests
{
	private static readonly string DomainNamespace = typeof(Site).Namespace!.Split('.')[0] + ".Domain";
	private static readonly string ApplicationNamespace = typeof(IUnitOfWork).Namespace!.Split('.')[0] + ".Application";
	private static readonly string InfrastructureNamespace = typeof(CmsDbContext).Namespace!.Split('.')[0] + ".Infrastructure";
	private static readonly string ApiNamespace = "CMS.Api";

	[Fact]
	public void Domain_MustNotDependOn_Application()
	{
		var result = Types.InAssembly(typeof(Site).Assembly)
			.ShouldNot().HaveDependencyOn(ApplicationNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Domain → Application"));
	}

	[Fact]
	public void Domain_MustNotDependOn_Infrastructure()
	{
		var result = Types.InAssembly(typeof(Site).Assembly)
			.ShouldNot().HaveDependencyOn(InfrastructureNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Domain → Infrastructure"));
	}

	[Fact]
	public void Domain_MustNotDependOn_Api()
	{
		var result = Types.InAssembly(typeof(Site).Assembly)
			.ShouldNot().HaveDependencyOn(ApiNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Domain → Api"));
	}

	[Fact]
	public void Application_MustNotDependOn_Infrastructure()
	{
		var result = Types.InAssembly(typeof(IUnitOfWork).Assembly)
			.ShouldNot().HaveDependencyOn(InfrastructureNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Application → Infrastructure"));
	}

	[Fact]
	public void Application_MustNotDependOn_Api()
	{
		var result = Types.InAssembly(typeof(IUnitOfWork).Assembly)
			.ShouldNot().HaveDependencyOn(ApiNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Application → Api"));
	}

	[Fact]
	public void Infrastructure_MustNotDependOn_Api()
	{
		var result = Types.InAssembly(typeof(CmsDbContext).Assembly)
			.ShouldNot().HaveDependencyOn(ApiNamespace)
			.GetResult();

		Assert.True(result.IsSuccessful, FormatFailure(result, "Infrastructure → Api"));
	}

	private static string FormatFailure(TestResult result, string rule) =>
		$"Layering violation [{rule}]: {string.Join(", ", result.FailingTypes?.Select(t => t.FullName) ?? [])}";
}
