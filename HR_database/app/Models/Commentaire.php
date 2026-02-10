<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Commentaire extends Model
{
    use HasFactory;
    protected $primaryKey = 'com_id'; // on définit le nom de la clé primaire
    protected $fillable = ['com_contenu', 'com_date', 'com_cli_id', 'com_exe_id'];// on définit les colonnes de la table

    public static function getCommentaires($keyword)
    {
        //cette méthode permet de récupérer tous les commentaires par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les commentaires
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table clients à la table commentaires
        return self::join('clients', 'commentaires.com_cli_id', '=', 'clients.cli_id')
                ->join('exercices', 'commentaires.com_exe_id', '=', 'exercices.exe_id')
                ->where('com_contenu', 'like', "%" . $keyword . "%")
                ->orWhere('com_date', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_prenom', 'like', "%" . $keyword . "%")
                ->orWhere('exercices.exe_description', 'like', "%" . $keyword . "%")
                ->select('commentaires.*', 'clients.cli_nom as client_nom', 'clients.cli_prenom as client_prenom', 'exercices.exe_description as exercice_description')
                ->get();
    }

    public static function getCommentaire($id)
    {
        //cette méthode permet de récupérer un commentaire par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le commentaire par son id
        return self::find($id);
    }

    public static function createCommentaire($data)
    {
        //cette méthode permet de créer un commentaire
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }

    public static function updateCommentaire($id, $data)
    {
        //cette méthode permet de mettre à jour un commentaire
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le commentaire par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $commentaire = self::find($id);
        if ($commentaire) {
            $commentaire->update($data);
            return $commentaire;
        }
        return null;
    }

    public static function deleteCommentaire($id)
    {
        //cette méthode permet de supprimer un commentaire
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le commentaire par son id
        //puis on utilise la méthode delete pour supprimer le commentaire
        $commentaire = self::find($id);
        if ($commentaire) {
            $commentaire->delete();
            return true;
        }
        return false;
    }
}

