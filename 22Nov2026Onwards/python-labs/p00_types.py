# p00 — types. C# cousin: int, string, bool, null, List, Dictionary.
# Run: python3 p00_types.py
# No class Program, no Main braces. This file IS the program.

name= "Amit"
years = 19
ctc_lakh = 42.5
immediet = True
missing= None
 
print("name: ",name, type(name))
print("years: ", years, type(years))
print("ctc_lakh: ",ctc_lakh,type(ctc_lakh))
print("immediet: ", immediet, type(immediet))
print("missng: ", missing, type(missing))

# f-string  ~ $"Hello {name}"
print(f"Hello {name}, {years} years in IT")

# Python has no compile-time type lock unless you add hints (p24).
# This is legal. In C# it would not compile:
# years = "nineteen"

if __name__ == "__main__":
    # ~ if this file is the entry point (not imported)
    print("entry: this file was run directly")