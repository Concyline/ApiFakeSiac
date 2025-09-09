using ApiFakeSiac.Util;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PermitirTudo"); // aplica a política


app.MapGet("/cliente", (bool cpf) =>
{

    var INSCRICAO = Generations.GerarIE();
    var RAZAO_SOCIAL = Generations.GerarRazaoSocial();
    var FANTASIA = Generations.GerarNomeFantasia();
    var EMAIL = Generations.GerarEmail();
    var DDD = Generations.GerarDDD();
    var TELEFONE = Generations.GerarTelefone();
    var FAX = Generations.GerarFax();
    var ENDERECO_FAT = Generations.GerarEndereco();
    var BAIRRO_FAT = Generations.GerarBairro();
    var CEP = Generations.GerarCep();
    var NUMERO = Generations.GerarNumero();

    var CGC = "";

    if (cpf)
    {
        CGC = Generations.GerarCpf(true);
    }
    else
    {
        CGC = Generations.GerarCnpj(true);
    }

    var fake = new
    {
        INSCRICAO,
        RAZAO_SOCIAL,
        FANTASIA,
        EMAIL,
        DDD,
        TELEFONE,
        FAX,
        ENDERECO_FAT,
        BAIRRO_FAT,
        CEP,
        NUMERO,
        CGC,
        OBSERVACAO = "Cliente de teste gerado através da API fake."
    };

    return Results.Ok(fake);
})
.WithName("Cliente");

//app.Urls.Add("http://+:80");

app.Run();
