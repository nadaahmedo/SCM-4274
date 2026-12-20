
pipeline {
    agent any

    options {
        timestamps()
    }

    environment {
        KUBECONFIG = 'C:\\Users\\HP\\.kube\\config'
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build, Test and Deploy') {
            steps {
                withEnv([
                    'PATH+DOCKER=C:\\Users\\HP\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin'
                ]) {
                    bat 'powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\\build-and-deploy.ps1"'
                }
            }
        }
    }

    post {
        always {
            archiveArtifacts artifacts: 'deployment.log', allowEmptyArchive: true
        }
    }
}
