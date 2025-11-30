var builder = DistributedApplication.CreateBuilder(args);

var studentApi = builder.AddProject<Projects.Edubest_Student_Api>("edubest-student-api");

builder.AddProject<Projects.Edubest_Teacher_Api>("edubest-teacher-api");

var parentApi= builder.AddProject<Projects.Edubest_Parent_Api>("edubest-parent-api");

builder.AddProject<Projects.Edubest_Admin_Api>("edubest-admin-api");

builder.AddProject<Projects.Edubest_Admin_FrontEnd>("edubest-admin-frontend");
builder.AddNpmApp("AngularAppsStudent", "../Edubest.Student.FrontEnd")
    .WithReference(studentApi)
    .WithHttpEndpoint(env:"PORT")
   .WithExternalHttpEndpoints();
builder.AddNpmApp("AngularAppsParent", "../Edubest.Parent.FrontEnd")
    .WithReference(parentApi)
    .WithHttpEndpoint(env:"PORT")
   .WithExternalHttpEndpoints();

builder.Build().Run();
