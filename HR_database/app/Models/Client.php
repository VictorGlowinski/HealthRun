<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Client extends Model
{
    use HasFactory;

    //on définit le nom de la table et la clé primaire
    protected $primaryKey = 'cli_id';  
    protected $fillable = [
        'cli_nom', 
        'cli_prenom', 
        'cli_adresse', 
        'cli_tel', 
        'cli_mail', 
        'cli_niveau_fitness', 
        'cli_mot_de_passe'
    ];

    public static function getClients($keyword)
    {
        //cette méthode permet de récupérer tous les clients par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les clients
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        return self::where('cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('cli_prenom', 'like', "%" . $keyword . "%")
                ->orWhere('cli_adresse', 'like', "%" . $keyword . "%")
                ->orWhere('cli_tel', 'like', "%" . $keyword . "%")
                ->orWhere('cli_mail', 'like', "%" . $keyword . "%")
                ->orWhere('cli_niveau_fitness', 'like', "%" . $keyword . "%")
                ->get();
    }

    public static function getClient($id)
    {
        //cette méthode permet de récupérer un client par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le client par son id
        return self::find($id);
    }

    public static function createClient($data)
    {
        //cette méthode permet de créer un client
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }

    public static function updateClient($id, $data)
    {
        //cette méthode permet de mettre à jour un client
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le client par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $client = self::find($id);
        if ($client) {
            $client->update($data);
            return $client;
        }
        return null;
    }

    public static function deleteClient($id)
    {
        //cette méthode permet de supprimer un client
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le client par son id
        //puis on utilise la méthode delete pour supprimer le client
        $client = self::find($id);
        if ($client) {
            $client->delete();
            return true;
        }
        return false;
    }
}
