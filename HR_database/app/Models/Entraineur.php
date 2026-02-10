<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Entraineur extends Model
{
    use HasFactory;
    protected $primaryKey = 'ent_id'; // on définit le nom de la clé primaire
    protected $fillable = ['ent_nom', 'ent_prenom', 'ent_specialite', 'ent_mail']; // on définit les colonnes de la table

    public static function getEntraineur($id){
        //cette méthode permet de récupérer un entraineur par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'entraineur par son id
        return self::find($id);
    }
    
    public static function getEntraineurs($keyword){
        //cette méthode permet de récupérer tous les entraineurs par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les entraineurs
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        return self::where('ent_nom', 'like', "%" . $keyword . "%")
                ->orWhere('ent_prenom', 'like', "%" . $keyword . "%")
                ->orWhere('ent_specialite', 'like', "%" . $keyword . "%")
                ->orWhere('ent_mail', 'like', "%" . $keyword . "%")
                ->get();

    }

    public static function createEntraineur($data){
        //cette méthode permet de créer un entraineur
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }
    public static function updateEntraineur($id, $data){
        //cette méthode permet de mettre à jour un entraineur
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'entraineur par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $entraineur = self::find($id);
        if($entraineur){
            $entraineur->update($data);
            return $entraineur;
        }
        return null;
    }
    public static function deleteEntraineur($id){
        //cette méthode permet de supprimer un entraineur
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'entraineur par son id
        //puis on utilise la méthode delete pour supprimer l'entraineur
        $entraineur = self::find($id);
        if($entraineur){
            $entraineur->delete();
            return true;
        }
        return false;
    }
}
