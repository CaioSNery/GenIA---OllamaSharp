using OllamaSharp;


var uri = new Uri("http://localhost:11434"); // Defifnir url do ollama
var ollama = new OllamaApiClient(uri); // Instancia do Client

var models = await ollama.ListLocalModelsAsync(); // Ver Modelos instalados
foreach (var model in models)
{
    Console.WriteLine(model.Name);

}

// ollama.PullModelAsync("NOME DO MODELO"); //Baixar Modelo

ollama.SelectedModel = "phi3:latest";

//Criando uma Instancia Ollama

var chat = new Chat(ollama);

// var prompt =  "You are one specialist weather, answer in just one setence";
// prompt += Environment.NewLine; QUEBRA DE LINHA
// prompt+= Console.ReadLine();
//ANTES DE FAZER A PERGUNTA ENTRO COM O PROMPT PARA UMA SETENCA MENOR. Compondo o contexto.

var prompt = Console.ReadLine();
await foreach (var answer in chat.SendAsync(prompt))
    Console.Write(answer);
Console.WriteLine();

Console.WriteLine("-----");

    
