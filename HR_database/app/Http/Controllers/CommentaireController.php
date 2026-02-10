<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Commentaire;

class CommentaireController extends Controller
{
    //
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des commentaires et appel la méthode getCommentaires
        // de la classe Commentaire
        $keyword = $request->query('keyword');
        $commentaires = Commentaire::getCommentaires($keyword);
        return response()->json($commentaires);
    }
    public function store(Request $request)
    {
        // cette méthode permet de créer un commentaire et appel la méthode createCommentaire
        $commentaire = Commentaire::createCommentaire($request->all());
        return response()->json($commentaire, 201);
    }
    public function show($id)
    {
        // cette méthode permet de récupérer un commentaire par son id et appel la méthode getCommentaire
        $commentaire = Commentaire::getCommentaire($id);
        if ($commentaire) {
            return response()->json($commentaire);
        } else {
            return response()->json(['message' => 'Commentaire not found'], 404);
        }
    }
    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un commentaire et appel la méthode updateCommentaire
        $commentaire = Commentaire::updateCommentaire($id, $request->all());
        if ($commentaire) {
            return response()->json($commentaire);
        } else {
            return response()->json(['message' => 'Commentaire not found'], 404);
        }
    }
    public function destroy($id)
    {
        // cette méthode permet de supprimer un commentaire et appel la méthode deleteCommentaire
        $success = Commentaire::deleteCommentaire($id);
        if ($success) {
            return response()->json(['message' => 'Commentaire deleted']);
        } else {
            return response()->json(['message' => 'Commentaire not found'], 404);
        }
    }
    
}
