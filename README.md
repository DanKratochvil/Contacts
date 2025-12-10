Aplikace nezobrazuje fotografii kontaktu, protože u žádného kontaktu jsem fotografii nenašel. 
Kontakty je možné vyhledávat buď podle celého emailu pomocí metody SearchContactByEmail (volá SearchCompanies) nebo při zaškrnutí checkboxu "Obsahuje text" jen části emailu pomocí metody SearchContactByEmailSubstr.
SearchContactByEmailSubstr načte všechny kontakty přes GetCompanies a vybere ty kde email ubsahuje zadaný substring.  
Každý zobrazený kontakt se ukládá do historie, ta se ukládá při stisku Uložit nebo ukončení aplikace do AppData\Local\Contacts_eWay\history.txt.
Do history.txt se ukládají jen názvy, aby se při aktualizaci kontaktu se vyhledaly aktuální údaje pomocí metody SearchContactByName
