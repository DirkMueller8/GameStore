using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
    new(1, "Street Rowdy", "Black humour", 20.01M, new DateOnly(2012,7,3)),
    new(2, "Heaven Light", "White humour", 8.01M, new DateOnly(2018,5,1))
];

app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

app.Run();
