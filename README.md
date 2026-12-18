FastInsert.SqlServer
=======

![Nuget](https://img.shields.io/nuget/v/FastInsert.SqlServer)

FastInsert is a .NET library to bulk insert objects into SQL Server tables.

It uses Source Generators to generate the conversion code during the build instead of using reflection during runtime.

### Prerequisites

The app needs to target .NET Standard 2.0 or any .NET implementation of it.

### Installation

Use the .NET CLI to install the package and its dependencies:

   ```sh
   dotnet add package FastInsert.SqlServer
   ```

### Usage

The classes targeted for conversion should have the `BulkInsert` attribute:

   ```csharp
   using FastInsert.SqlServer;
   
   namespace MyProject;
   
   [BulkInsert]
   public class Customer
   {
   }
   ```

The batch size will be 10000 by default, but it can be customized:

   ```csharp
   using FastInsert.SqlServer;
   
   namespace MyProject;
   
   [BulkInsert(5000)]
   public class Customer
   {
   }
   ```

By default, the class will be mapped to a table with the same name, but this can be overridden using `System.ComponentModel.DataAnnotations.Schema.TableAttribute`:

   ```csharp
   [Table("Customers")]
   public class Customer
   {
   }
   ```

By default, the properties will be mapped to columns with the same name. The name can be overridden using `System.ComponentModel.DataAnnotations.Schema.ColumnAttribute`:

   ```csharp
   public class Customer
   {
       [Column("phone_number")]
       public string PhoneNumber { get; set; }
   }
   ```

To exclude a property from the mapping, use `System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute`:

   ```csharp
   public class Customer
   {
       [NotMapped]
       public int Migrated { get; set; }
   }
   ```

To insert the data, you need to inject `FastInsert.SqlServer.IDataWriter<T>`.

   ```csharp
   public class CustomerService(IDataWriter<Customer> dataWriter)
   {
       public Task SaveCustomer(Customer customer, CancellationToken cancellationToken)
       {
           return dataWriter.WriteAsync(customers, cancellationToken);
       }
   }
   ```
The row gets added to a batch when you call `FastInsert.SqlServer.IDataWriter<T>.WriteAsync` and the batch gets flushed automatically when it reaches its limit. To flush the batch manually, call `FastInsert.SqlServer.IDataWriter<T>.FlushAsync`.

You can configure dependency injection by calling an extension method:

   ```csharp
   using FastInsert.DependencyInjection;
   
   var builder = Host.CreateApplicationBuilder(args);
   
   builder.Services.AddFastInsert();
   ```

## Contributing

Pull requests are welcome, but please open an issue first to discuss your idea.

## License

Distributed under the GPL-3.0 License. See `LICENSE` for more information.

## Changelog

### 1.5.0 (2026-12-17)

* Add batch support

### 1.4.0 (2026-12-17)

* Reuse SqlBulkCopy
* Add support for custom table names

### 1.3.0 (2026-11-20)

* Add support for excluding properties from the mapping

### 1.2.0 (2026-11-18)

* Downgrade to .NET Standard 2.0 for IDE compatibility
* SQL Server writer optimization

### 1.1.0 (2024-02-20)

* Add support for nested classes

### 1.0.0 (2024-01-23)

* First release
