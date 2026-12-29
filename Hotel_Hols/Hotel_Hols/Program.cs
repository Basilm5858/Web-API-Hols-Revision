using Hotel_Hols.Data;
using Hotel_Hols.Mapper;
using Hotel_Hols.Models;
using Hotel_Hols.Repos.Implementations;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<My_app_context>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("conn"))
    );

builder.Services.AddAutoMapper(x => x.AddProfile<ProfileMapping>());

builder.Services.AddScoped<IGenericRepo<Department>,GenericRepo<Department>>();
builder.Services.AddScoped<IStaff,StaffCustomRepo>();
builder.Services.AddScoped<IGuest, GuestCustomRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
