# main.py
from fastapi import FastAPI
from pydantic import BaseModel
import uvicorn
import os
import time  # Dodajemo time za simulaciju "pisanja"


# Klasa za format ulaznih podataka (poruke)
class ChatRequest(BaseModel):
    message: str


app = FastAPI()


# Funkcija za čitanje datoteke i traženje odgovora
def get_answer_from_file(question: str):
    # Standardiziraj pitanje: mala slova, ukloni razmake i upitnik
    normalized_question = question.lower().strip().replace('?', '')

    # Korištenje os.path za sigurno pronalaženje vitez.txt, pretpostavljajući da je u istom folderu
    file_path = os.path.join(os.path.dirname(__file__), "vitez.txt")

    try:
        # Otvaranje datoteke sa UTF-8 enkodingom (zbog naših znakova č,ć,š,ž)
        with open(file_path, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if not line or '|' not in line:
                    continue  # Preskoči prazne linije ili pogrešan format

                # Dijeli liniju samo jednom, osiguravajući da odgovor može sadržavati |
                key, value = line.split('|', 1)
                normalized_key = key.lower().strip()  # Ključ iz datoteke

                # Logika pretraživanja
                # Provjera: Da li se KLJUČNA FRAZA iz vitez.txt nalazi unutar pitanja koje je poslao korisnik?
                if normalized_key in normalized_question:
                    return value.strip()

                # Provjera: Da li je pitanje jednako ključu iz datoteke?
                if normalized_question == normalized_key:
                    return value.strip()

    except FileNotFoundError:
        # Greška ako datoteka nije pronađena. (Provjerite Build Action ako se ova greška pojavi)
        return "Greška na serveru: Datoteka vitez.txt nije pronađena. Provjerite putanju."
    except Exception as e:
        # Uhvati druge potencijalne greške
        return f"Došlo je do greške prilikom čitanja datoteke: {e}"

    # Ako nema podudaranja nakon pretrage cijele datoteke
    return "Žao mi je, ne znam odgovor na to pitanje. (Pokušajte sa jednostavnijom frazom.)"


@app.post("/chat")
async def chat(req: ChatRequest):
    # Simuliraj kašnjenje da bi MAUI aplikacija imala vremena da pokaže "AI piše..."
    time.sleep(0.5)

    # Pozovi funkciju za dobijanje odgovora iz vitez.txt
    reply = get_answer_from_file(req.message)

    return {"response": reply}


if __name__ == "__main__":
    # Pokretanje servera na 0.0.0.0 (za pristup iz emulatora/fizičkog uređaja) na portu 8000
    print("FastAPI server pokrenut na http://0.0.0.0:8000")
    uvicorn.run(app, host="0.0.0.0", port=8000)