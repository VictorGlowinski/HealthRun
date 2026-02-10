<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Progression extends Model
{
    use HasFactory;
    protected $primaryKey = 'pro_id'; // on définit le nom de la clé primaire
    protected $fillable = ['pro_date', 'pro_indicateur', 'pro_valeur', 'pro_temps', 'pro_cli_id']; // on définit les colonnes de la table

    public static function getProgressions($keyword){
        //cette méthode permet de récupérer toutes les progressions par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne toutes les progressions
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table clients à la table progressions
        return self::join('clients', 'progressions.pro_cli_id', '=', 'clients.cli_id')
                ->where('pro_date', 'like', "%" . $keyword . "%")
                ->orWhere('pro_indicateur', 'like', "%" . $keyword . "%")
                ->orWhere('pro_valeur', 'like', "%" . $keyword . "%")
                ->orWhere('pro_temps', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_prenom', 'like', "%" . $keyword . "%")
                ->select('progressions.*', 'clients.cli_nom as client_nom', 'clients.cli_prenom as client_prenom')
                ->get();
    }
    public static function getProgression($id){
        //cette méthode permet de récupérer une progression par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la progression par son id
        return self::find($id);
    }
    public static function createProgression($data){
        //cette méthode permet de créer une progression
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }
    public static function updateProgression($id, $data){
        //cette méthode permet de mettre à jour une progression
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la progression par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $progression = self::find($id);
        if($progression){
            $progression->update($data);
            return $progression;
        }
        return null;
    }
    public static function deleteProgression($id){
        //cette méthode permet de supprimer une progression
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la progression par son id
        //puis on utilise la méthode delete pour supprimer la progression
        $progression = self::find($id);
        if($progression){
            $progression->delete();
            return true;
        }
        return false;
    }
    
}
