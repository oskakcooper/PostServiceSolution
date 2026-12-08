using PostService.BusinessLogic;
using PostService.DataAccess;
using PostService.Dtos;
using PostService.Mappings;

var builder = WebApplication.CreateBuilder(args);

// ПР-39, ПР-41: реєстрація сервісів у контейнері служб
builder.Services.AddScoped<IPostingRepository, PostingRepository>();
builder.Services.AddScoped<IPostingService, PostingService>();

// Дозвіл запитів від веб-клієнта (інший порт = інше джерело)
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// ПР-51: Swagger із XML-документацією всіх проєктів рішення
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "PostService*.xml"))
        options.IncludeXmlComments(xml);
});

var app = builder.Build();

// ПР-41: міграція бази даних до першого запиту
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<IPostingRepository>().CreateDb();
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

// ПР-36: перевірочний маршрут
app.MapGet("/", () => "Це API поштового клієнта")
    .WithSummary("Перевірка роботи сервісу")
    .WithDescription("Повертає текст «Це API поштового клієнта», якщо сервер запущено.");

var postings = app.MapGroup("/postings").WithTags("Postings");

// ПР-37, ПР-39: CRUD поштових відправлень
postings.MapGet("/", (IPostingService service) =>
        Results.Ok(service.GetAll().Select(PostingMapper.ToPostingGetDto)))
    .WithSummary("Список відправлень")
    .WithDescription("Повертає всі поштові відправлення, збережені в базі даних.")
    .Produces<List<PostingGetDto>>();

postings.MapGet("/{id:int}", (int id, IPostingService service) =>
    {
        var posting = service.Find(id);
        return posting is null ? Results.NotFound() : Results.Ok(PostingMapper.ToPostingGetDto(posting));
    })
    .WithSummary("Відправлення за ідентифікатором")
    .WithDescription("Повертає одне відправлення. Параметр id — ідентифікатор запису. Якщо запису немає — 404.")
    .Produces<PostingGetDto>()
    .Produces(StatusCodes.Status404NotFound);

postings.MapPost("/", (PostingPostDto postDto, IPostingService service) =>
    {
        var newPosting = PostingMapper.ToPosting(postDto);
        var errors = service.Validate(newPosting);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var saved = service.Create(newPosting);
        var resultDto = PostingMapper.ToPostingGetDto(saved);
        return Results.Created($"/postings/{resultDto.Id}", resultDto);
    })
    .WithSummary("Створення відправлення")
    .WithDescription("Приймає дані нового відправлення (PostingPostDto), перевіряє їх і зберігає. Id та CreatedAt присвоює сервер.")
    .Produces<PostingGetDto>(StatusCodes.Status201Created)
    .ProducesValidationProblem();

postings.MapPut("/{id:int}", (int id, PostingPutDto putDto, IPostingService service) =>
    {
        if (putDto.Id != 0 && putDto.Id != id)
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Id"] = ["Id у шляху і в тілі запиту не збігаються."]
            });
        putDto.Id = id;

        var posting = PostingMapper.ToPosting(putDto);
        var errors = service.Validate(posting);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var updated = service.Update(posting);
        return updated is null ? Results.NotFound() : Results.Ok(PostingMapper.ToPostingGetDto(updated));
    })
    .WithSummary("Редагування відправлення")
    .WithDescription("Оновлює відправлення з ідентифікатором id даними з тіла запиту (PostingPutDto).")
    .Produces<PostingGetDto>()
    .ProducesValidationProblem()
    .Produces(StatusCodes.Status404NotFound);

postings.MapDelete("/{id:int}", (int id, IPostingService service) =>
        service.Delete(id) > 0 ? Results.NoContent() : Results.NotFound())
    .WithSummary("Видалення відправлення")
    .WithDescription("Видаляє відправлення з ідентифікатором id. Повертає 204, якщо запис видалено, або 404.")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

app.Run();
