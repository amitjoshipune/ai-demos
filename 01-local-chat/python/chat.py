# import ollama
# messages = [{"role": "system", "content": "You are llama3.2 running locally via Ollama. Answer in at most 3 lines."}]
# while True:
#     q = input("You: ")
#     if not q.strip():
#         break
#     messages.append({"role": "user", "content": q})
#     r = ollama.chat(model="llama3.2", messages=messages)
#     print("AI:", r["message"]["content"])
#     messages.append(r["message"])
import ollama

OLLAMA_URL = "http://127.0.0.1:11434"
MODEL = "llama3.2"

client = ollama.Client(host=OLLAMA_URL)
messages = [
    {
        "role": "system",
        "content": "You are llama3.2 running locally via Ollama. Answer in at most 3 lines.",
    }
]

print("Chat at", OLLAMA_URL, "model", MODEL)
print("Empty line = quit.")

while True:
    q = input("You: ")
    if not q.strip():
        break
    messages.append({"role": "user", "content": q})
    try:
        r = client.chat(model=MODEL, messages=messages)
        text = r["message"]["content"]
        print("AI:", text)
        messages.append(r["message"])
    except Exception as ex:
        print("Error:", ex)
        print("Is Ollama running?  ollama list")
        print("Then: curl", OLLAMA_URL + "/api/tags")
        messages.pop()