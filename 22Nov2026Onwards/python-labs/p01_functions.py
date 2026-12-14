# p01 — functions. C# cousin: static method in Program.
# Run: python3 p01_functions.py

def add(a,b):
    return a + b

def greet(name, city="Pune"):
    # default arg  ~ optional parameter
    return f"{name} from {city}"

def add_typed(a:int, b:int) -> int:
    # hints only. Python does not enforce them at runtime.
    return a+b

def add(a:str, b:str) ->str:
    return a+b


print(add(45,78))
print(greet("Amit Joshi"))
print(greet("Amit", "Hinjewadi"))
print(add_typed(2,4))
print(add("405","780"))