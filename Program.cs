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

    var inscricao = Generations.GerarIE();
    var razao = Generations.GerarRazaoSocial();
    var fantasia = Generations.GerarNomeFantasia();
    var email = Generations.GerarEmail();
    var ddd = Generations.GerarDDD();
    var telefone = Generations.GerarTelefone();
    var fax = Generations.GerarFax();
    var endereco = Generations.GerarEndereco();
    var bairro = Generations.GerarBairro();
    var cep = Generations.GerarCep();
    var numero = Generations.GerarNumero();

    var cgc = "";

    if (cpf)
    {
        cgc = Generations.GerarCpf(true);
    }
    else
    {
        cgc = Generations.GerarCnpj(true);
    }

    var fake = new
    {
        inscricao,
        razao,
        fantasia,
        email,
        ddd,
        telefone,
        fax,
        endereco,
        bairro,
        cep,
        numero,
        cgc,
        observacao = "Cliente de teste gerado atraves da API fake."
    };

    return Results.Ok(fake);
})
.WithName("Cliente");

//app.Urls.Add("http://+:80");

app.Run();
