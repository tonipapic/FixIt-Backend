pipeline {
    agent any

    environment {
        IMAGE_NAME = "fixit-api"
        CONTAINER_NAME = "fixit-api"
        DB_CONN = credentials('fixit-db-conn')
        JWT_KEY = credentials('fixit-jwt-key')
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Docker Build') {
            steps {
                sh "docker build -t ${IMAGE_NAME}:${BUILD_NUMBER} -t ${IMAGE_NAME}:latest ."
            }
        }

        stage('Deploy Container') {
            steps {
                sh """
                    docker rm -f ${CONTAINER_NAME} || true
                    docker run -d \
                        --name ${CONTAINER_NAME} \
                        --network fixit-net \
                        --restart unless-stopped \
                        -p 5050:8080 \
                        -e ASPNETCORE_ENVIRONMENT=Test \
                        -e ConnectionStrings__FixIt="${DB_CONN}" \
                        -e JWT__Key="${JWT_KEY}" \
                        -v fixit_uploads:/app/wwwroot/uploads \
                        ${IMAGE_NAME}:latest
                """
            }
        }
    }

    post {
        always {
            sh 'docker image prune -f || true'
        }
    }
}
