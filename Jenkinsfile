
pipeline {
    agent any

    options {
        timestamps()
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build, Test and Deploy') {
            steps {
                bat 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\\build-and-deploy.ps1"'
            }
        }
    }

    post {
        always {
            archiveArtifacts artifacts: 'deployment.log', allowEmptyArchive: true
        }
    }
}
